package com.example.depot.service;

import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

import org.springframework.data.domain.Page;
import org.springframework.data.domain.Sort;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import com.example.depot.dto.CatalogDtos.CategoryResponse;
import com.example.depot.dto.CatalogDtos.NewProductRequest;
import com.example.depot.dto.CatalogDtos.ProductResponse;
import com.example.depot.dto.CatalogDtos.ProductUpdateRequest;
import com.example.depot.dto.PageResponse;
import com.example.depot.exception.ApiException;
import com.example.depot.model.Category;
import com.example.depot.model.Product;
import com.example.depot.repository.CategoryRepository;
import com.example.depot.repository.CategoryRepository.ProductCount;
import com.example.depot.repository.ProductRepository;
import com.example.depot.repository.StockRepository;
import com.example.depot.repository.StockRepository.Availability;
import com.example.depot.util.Pages;

/** What the shop sells. */
@Service
public class CatalogService {

    private final CategoryRepository categories;
    private final ProductRepository products;
    private final StockRepository stock;

    public CatalogService(CategoryRepository categories, ProductRepository products, StockRepository stock) {
        this.categories = categories;
        this.products = products;
        this.stock = stock;
    }

    @Transactional(readOnly = true)
    public List<CategoryResponse> categories() {
        Map<Long, Long> counts = categories.countActiveProducts().stream()
                .collect(Collectors.toMap(ProductCount::getCategoryId, ProductCount::getProducts));
        return categories.findAllByOrderByName().stream()
                .map(c -> new CategoryResponse(c.getId(), c.getName(), counts.getOrDefault(c.getId(), 0L)))
                .toList();
    }

    /** Products on sale by name, with how many of each can still be ordered. */
    @Transactional(readOnly = true)
    public PageResponse<ProductResponse> search(Long categoryId, String text, int page, int size) {
        String wanted = text == null || text.isBlank() ? null : text.trim();
        Page<Product> found = products.search(categoryId, wanted, Pages.of(page, size, Sort.by("name", "id")));
        List<Long> ids = found.getContent().stream().map(Product::getId).toList();
        Map<Long, Long> available = ids.isEmpty() ? Map.of() : stock.availableForAll(ids).stream()
                .collect(Collectors.toMap(Availability::getProductId, Availability::getAvailable));
        return PageResponse.of(found, p -> toResponse(p, available.getOrDefault(p.getId(), 0L)));
    }

    @Transactional(readOnly = true)
    public ProductResponse get(Long id) {
        Product product = products.findWithCategory(id).orElseThrow(() -> ApiException.notFound("product", id));
        return toResponse(product, stock.availableFor(id));
    }

    @Transactional
    public ProductResponse create(NewProductRequest request) {
        if (products.findBySku(request.sku()).isPresent()) {
            throw ApiException.conflict("SKU " + request.sku() + " is taken");
        }
        Product product = products.save(new Product(request.sku(), request.name().trim(),
                category(request.categoryId()), request.priceCents()));
        return toResponse(product, 0);
    }

    /** A new price applies to orders placed from now on; orders already placed keep theirs. */
    @Transactional
    public ProductResponse update(Long id, ProductUpdateRequest request) {
        Product product = products.findWithCategory(id).orElseThrow(() -> ApiException.notFound("product", id));
        product.update(request.name().trim(), category(request.categoryId()), request.priceCents(),
                request.active());
        return toResponse(product, stock.availableFor(id));
    }

    private Category category(Long id) {
        return categories.findById(id).orElseThrow(() -> ApiException.badRequest("categoryId: no category " + id));
    }

    private static ProductResponse toResponse(Product product, long available) {
        return new ProductResponse(product.getId(), product.getSku(), product.getName(),
                product.getCategory().getId(), product.getCategory().getName(), product.getPriceCents(),
                product.isActive(), available);
    }
}
