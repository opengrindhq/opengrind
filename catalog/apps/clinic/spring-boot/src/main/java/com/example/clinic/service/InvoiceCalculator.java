package com.example.clinic.service;

import java.math.BigDecimal;
import java.util.List;

import org.springframework.stereotype.Component;

import com.example.clinic.util.Money;

/**
 * The clinic's billing rule, in one place:
 * <ol>
 * <li>each line is quantity times unit price; the subtotal is the sum of the lines;</li>
 * <li>the discount is the discount percent of the subtotal;</li>
 * <li>the insurer pays its cover percent of what is left after the discount;</li>
 * <li>the patient pays the rest.</li>
 * </ol>
 * Every step is rounded half up to the cent (see {@link Money}).
 */
@Component
public class InvoiceCalculator {

    public record Line(String description, int quantity, BigDecimal unitPrice) {
    }

    public record Totals(List<BigDecimal> lineAmounts, BigDecimal subtotal, BigDecimal discount,
            BigDecimal insuranceShare, BigDecimal patientDue) {
    }

    public Totals calculate(List<Line> lines, int discountPercent, int coverPercent) {
        if (discountPercent < 0 || discountPercent > 100 || coverPercent < 0 || coverPercent > 100) {
            throw new IllegalArgumentException("percentages must be between 0 and 100");
        }
        List<BigDecimal> amounts = lines.stream()
                .map(line -> Money.times(line.unitPrice(), line.quantity()))
                .toList();
        BigDecimal subtotal = Money.sum(amounts);
        BigDecimal discount = Money.percentOf(subtotal, discountPercent);
        BigDecimal afterDiscount = subtotal.subtract(discount);
        BigDecimal insurance = Money.percentOf(afterDiscount, coverPercent);
        BigDecimal due = afterDiscount.subtract(insurance);
        return new Totals(amounts, subtotal, discount, insurance, Money.of(due));
    }
}
