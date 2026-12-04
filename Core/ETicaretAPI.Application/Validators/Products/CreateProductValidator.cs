using ETicaretAPI.Application.ViewModels.Products;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETicaretAPI.Application.Validators.Products
{
    public class CreateProductValidator : AbstractValidator<VM_Create_Product>
    {
        public CreateProductValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty()
                .NotNull()
                .WithMessage("Ürün adı boş geçilemez")
                .MaximumLength(150)
                .MinimumLength(3)
                .WithMessage("Ürün adı 3 ile 150 karakter arasında olmalıdır");

            RuleFor(p => p.Stock)
                .NotEmpty()
                .NotNull()
                .WithMessage("Stok alanı boş geçilemez")
                .Must(s => s >= 0)
                .WithMessage("Stok alanı negatif olamaz");

            RuleFor(p => p.Price)
                    .NotEmpty()
                    .NotNull()
                    .WithMessage("Fiyat alanı boş geçilemez")
                    .Must(p => p >= 0)
                    .WithMessage("Fiyat alanı negatif olamaz");

        }
    }
}
