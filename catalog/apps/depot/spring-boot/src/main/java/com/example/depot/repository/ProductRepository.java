package com.example.depot.repository;

import java.util.Optional;

import org.springframework.data.domain.Page;
import org.springframework.data.domain.Pageable;
import org.springframework.data.jpa.repository.EntityGraph;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;

import com.example.depot.model.Product;

public interface ProductRepository extends JpaRepository<Product, Long> {

    Optional<Product> findBySku(String sku);

    @EntityGraph(attributePaths = "category")
    @Query("select p from Product p where p.id = :id")
    Optional<Product> findWithCategory(Long id);

    /**
     * Products on sale, optionally in one category and matching a search text in their name or
     * SKU, in any case. Either filter may be null.
     */
    @EntityGraph(attributePaths = "category")
    @Query(value = "select p from Product p where p.active = true "
            + "and (:categoryId is null or p.category.id = :categoryId) "
            + "and (:text is null or lower(p.name) like lower(concat('%', :text, '%')) "
            + "or lower(p.sku) like lower(concat('%', :text, '%')))",
            countQuery = "select count(p) from Product p where p.active = true "
            + "and (:categoryId is null or p.category.id = :categoryId) "
            + "and (:text is null or lower(p.name) like lower(concat('%', :text, '%')) "
            + "or lower(p.sku) like lower(concat('%', :text, '%')))")
    Page<Product> search(Long categoryId, String text, Pageable pageable);
}
