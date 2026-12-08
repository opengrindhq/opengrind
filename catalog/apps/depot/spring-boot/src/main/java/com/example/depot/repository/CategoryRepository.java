package com.example.depot.repository;

import java.util.List;

import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;

import com.example.depot.model.Category;

public interface CategoryRepository extends JpaRepository<Category, Long> {

    List<Category> findAllByOrderByName();

    interface ProductCount {
        Long getCategoryId();

        long getProducts();
    }

    /** How many products each category has on sale; a category with none is left out. */
    @Query("select p.category.id as categoryId, count(p) as products from Product p where p.active = true "
            + "group by p.category.id")
    List<ProductCount> countActiveProducts();
}
