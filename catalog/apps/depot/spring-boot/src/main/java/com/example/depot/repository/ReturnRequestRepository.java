package com.example.depot.repository;

import java.util.Collection;
import java.util.List;

import org.springframework.data.domain.Page;
import org.springframework.data.domain.Pageable;
import org.springframework.data.jpa.repository.EntityGraph;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;

import com.example.depot.model.ReturnRequest;

public interface ReturnRequestRepository extends JpaRepository<ReturnRequest, Long> {

    @Override
    @EntityGraph(attributePaths = "order")
    Page<ReturnRequest> findAll(Pageable pageable);

    @EntityGraph(attributePaths = "order")
    Page<ReturnRequest> findByStatus(ReturnRequest.Status status, Pageable pageable);

    List<ReturnRequest> findByOrderId(Long orderId);

    @Query("select coalesce(sum(rl.quantity), 0) from ReturnLine rl "
            + "where rl.orderLine.id = :orderLineId and rl.returnRequest.status in :statuses")
    long sumQuantity(Long orderLineId, Collection<ReturnRequest.Status> statuses);

    /** Units of an order line that its returns already cover. */
    default long alreadyReturned(Long orderLineId) {
        return sumQuantity(orderLineId, List.of(ReturnRequest.Status.REQUESTED, ReturnRequest.Status.REFUNDED));
    }
}
