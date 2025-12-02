using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace WebApplication8.Models;

public partial class MarketsContext : DbContext
{
    public MarketsContext()
    {
    }

    public MarketsContext(DbContextOptions<MarketsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<DetallePedido> DetallePedidos { get; set; }

    public virtual DbSet<Domicilio> Domicilios { get; set; }

    public virtual DbSet<Hallazgo> Hallazgos { get; set; }

    public virtual DbSet<Marca> Marcas { get; set; }

    public virtual DbSet<MetodosPago> MetodosPagos { get; set; }

    public virtual DbSet<Pedido> Pedidos { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<TallaStock> TallaStocks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Vendedore> Vendedores { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("categorias");

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.NombreCategoria)
                .HasMaxLength(255)
                .HasColumnName("nombre_categoria");
        });

        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("PRIMARY");

            entity.ToTable("detalle_pedido");

            entity.HasIndex(e => e.IdPedido, "FKh10qteor08f4cbxhsf97qtgyk");

            entity.HasIndex(e => e.IdProducto, "FKjfm9pk0w2eag8tx8lu6pbego6");

            entity.Property(e => e.IdDetalle)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_detalle");
            entity.Property(e => e.Cantidad)
                .HasColumnType("int(11)")
                .HasColumnName("cantidad");
            entity.Property(e => e.IdPedido)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_pedido");
            entity.Property(e => e.IdProducto)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_producto");
            entity.Property(e => e.PrecioUnitario)
                .HasPrecision(10, 2)
                .HasColumnName("precio_unitario");

            entity.HasOne(d => d.IdPedidoNavigation).WithMany(p => p.DetallePedidos)
                .HasForeignKey(d => d.IdPedido)
                .HasConstraintName("FKh10qteor08f4cbxhsf97qtgyk");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.DetallePedidos)
                .HasForeignKey(d => d.IdProducto)
                .HasConstraintName("FKjfm9pk0w2eag8tx8lu6pbego6");
        });

        modelBuilder.Entity<Domicilio>(entity =>
        {
            entity.HasKey(e => e.IdDomicilio).HasName("PRIMARY");

            entity.ToTable("domicilios");

            entity.HasIndex(e => e.IdPedido, "UK3x2p4xexn0hwqym1gmrarodwj").IsUnique();

            entity.Property(e => e.IdDomicilio)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_domicilio");
            entity.Property(e => e.Ciudad)
                .HasMaxLength(255)
                .HasColumnName("ciudad");
            entity.Property(e => e.DireccionEnvio)
                .HasColumnType("text")
                .HasColumnName("direccion_envio");
            entity.Property(e => e.EstadoEnvio)
                .HasMaxLength(30)
                .HasColumnName("estado_envio");
            entity.Property(e => e.FechaEnvio).HasColumnName("fecha_envio");
            entity.Property(e => e.IdPedido)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_pedido");

            entity.HasOne(d => d.IdPedidoNavigation).WithOne(p => p.Domicilio)
                .HasForeignKey<Domicilio>(d => d.IdPedido)
                .HasConstraintName("FKtoa54s45iyhdiujcuc74ftknr");
        });

        modelBuilder.Entity<Hallazgo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("hallazgo");

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.Fecha)
                .HasMaxLength(6)
                .HasColumnName("fecha");
            entity.Property(e => e.Prueba)
                .HasMaxLength(255)
                .HasColumnName("prueba");
            entity.Property(e => e.Resultado)
                .HasMaxLength(255)
                .HasColumnName("resultado");
            entity.Property(e => e.Tipo)
                .HasMaxLength(255)
                .HasColumnName("tipo");
        });

        modelBuilder.Entity<Marca>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("marca");

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.NombreMarca)
                .HasMaxLength(255)
                .HasColumnName("nombre_marca");
        });

        modelBuilder.Entity<MetodosPago>(entity =>
        {
            entity.HasKey(e => e.IdMetodo).HasName("PRIMARY");

            entity.ToTable("metodos_pago");

            entity.Property(e => e.IdMetodo)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_metodo");
            entity.Property(e => e.Activo)
                .HasColumnType("bit(1)")
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.IdPedido).HasName("PRIMARY");

            entity.ToTable("pedidos");

            entity.HasIndex(e => e.IdMetodo, "FK5xlf5lmlqbueacxocah47ppip");

            entity.HasIndex(e => e.IdUsuario, "FK7cacrf7axyebjluudv3jqjgre");

            entity.Property(e => e.IdPedido)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_pedido");
            entity.Property(e => e.EstadoPedido)
                .HasMaxLength(30)
                .HasColumnName("estado_pedido");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("timestamp")
                .HasColumnName("fecha");
            entity.Property(e => e.IdMetodo)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_metodo");
            entity.Property(e => e.IdUsuario)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_usuario");
            entity.Property(e => e.Total)
                .HasPrecision(10, 2)
                .HasColumnName("total");

            entity.HasOne(d => d.IdMetodoNavigation).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.IdMetodo)
                .HasConstraintName("FK5xlf5lmlqbueacxocah47ppip");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK7cacrf7axyebjluudv3jqjgre");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("producto");

            entity.HasIndex(e => e.VendedorId, "FK45nlay7j3qefmiid98xw8slf4");

            entity.HasIndex(e => e.MarcaId, "FK868tnrt85f21kgcvt9bftgr8r");

            entity.HasIndex(e => e.CategoriasId, "FKhqvrsckxwaq2sb8paneajokya");

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasColumnType("bit(1)")
                .HasColumnName("activo");
            entity.Property(e => e.CategoriasId)
                .HasColumnType("bigint(20)")
                .HasColumnName("categorias_id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.EstadoProducto)
                .HasMaxLength(255)
                .HasColumnName("estado_producto");
            entity.Property(e => e.FechaAgregacion).HasColumnName("fecha_agregacion");
            entity.Property(e => e.Imagen)
                .HasMaxLength(255)
                .HasColumnName("imagen");
            entity.Property(e => e.MarcaId)
                .HasColumnType("bigint(20)")
                .HasColumnName("marca_id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .HasColumnName("nombre");
            entity.Property(e => e.Precio).HasColumnName("precio");
            entity.Property(e => e.Stock)
                .HasColumnType("int(11)")
                .HasColumnName("stock");
            entity.Property(e => e.VendedorId)
                .HasColumnType("bigint(20)")
                .HasColumnName("vendedor_id");

            entity.HasOne(d => d.Categorias).WithMany(p => p.Productos)
                .HasForeignKey(d => d.CategoriasId)
                .HasConstraintName("FKhqvrsckxwaq2sb8paneajokya");

            entity.HasOne(d => d.Marca).WithMany(p => p.Productos)
                .HasForeignKey(d => d.MarcaId)
                .HasConstraintName("FK868tnrt85f21kgcvt9bftgr8r");

            entity.HasOne(d => d.Vendedor).WithMany(p => p.Productos)
                .HasForeignKey(d => d.VendedorId)
                .HasConstraintName("FK45nlay7j3qefmiid98xw8slf4");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("roles");

            entity.HasIndex(e => e.Rolname, "UKdy87dand3kd293kyqfia14y6e").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.Rolname).HasColumnName("rolname");
        });

        modelBuilder.Entity<TallaStock>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("talla_stock");

            entity.HasIndex(e => e.ProductoId, "FKli8e2brlfqckdng8ty7o7xc8b");

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.ProductoId)
                .HasColumnType("bigint(20)")
                .HasColumnName("producto_id");
            entity.Property(e => e.Stock)
                .HasColumnType("int(11)")
                .HasColumnName("stock");
            entity.Property(e => e.Talla)
                .HasMaxLength(255)
                .HasColumnName("talla");

            entity.HasOne(d => d.Producto).WithMany(p => p.TallaStocks)
                .HasForeignKey(d => d.ProductoId)
                .HasConstraintName("FKli8e2brlfqckdng8ty7o7xc8b");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("users");

            entity.HasIndex(e => e.RolId, "FKgqf6aajl2lwd68xv9ypxpo7ra");

            entity.HasIndex(e => e.Username, "UKr43af9ap4edm43mmtq01oddj6").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .HasColumnName("address");
            entity.Property(e => e.CreatedAt)
                .HasMaxLength(6)
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.IsActive)
                .HasColumnType("bit(1)")
                .HasColumnName("is_active");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
            entity.Property(e => e.Phone)
                .HasMaxLength(255)
                .HasColumnName("phone");
            entity.Property(e => e.RolId)
                .HasColumnType("bigint(20)")
                .HasColumnName("rol_id");
            entity.Property(e => e.UpdatedAt)
                .HasMaxLength(6)
                .HasColumnName("updated_at");
            entity.Property(e => e.Username).HasColumnName("username");

            entity.HasOne(d => d.Rol).WithMany(p => p.Users)
                .HasForeignKey(d => d.RolId)
                .HasConstraintName("FKgqf6aajl2lwd68xv9ypxpo7ra");
        });

        modelBuilder.Entity<Vendedore>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("vendedores");

            entity.HasIndex(e => e.UserId, "UK873pbbsamc3lfs74serjhapk9").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.City)
                .HasMaxLength(255)
                .HasColumnName("city");
            entity.Property(e => e.UserId)
                .HasColumnType("bigint(20)")
                .HasColumnName("user_id");

            entity.HasOne(d => d.User).WithOne(p => p.Vendedore)
                .HasForeignKey<Vendedore>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK4b44dtn5wlqn994cos1d51pja");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
