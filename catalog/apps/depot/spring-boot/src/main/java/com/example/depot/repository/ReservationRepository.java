package com.example.depot.repository;

import java.util.Collection;
import java.util.List;

import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;

import com.example.depot.model.Reservation;

public interface ReservationRepository extends JpaRepository<Reservation, Long> {

    /** The reservations of some orders that are still ACTIVE, with their shelves and lines, in pick order. */
    @Query("select r from Reservation r join fetch r.stock s join fetch s.location loc "
            + "join fetch r.orderLine l join fetch l.product "
            + "where l.order.id in :orderIds and r.status = :status order by l.order.id, loc.code, l.id")
    List<Reservation> findForOrders(Collection<Long> orderIds, Reservation.Status status);

    default List<Reservation> findActiveForOrders(Collection<Long> orderIds) {
        return findForOrders(orderIds, Reservation.Status.ACTIVE);
    }
}
