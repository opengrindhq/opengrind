class Solution {
    public double calculateTax(int[][] brackets, int income) {
        double tax = 0.0;
        int edge = 0;
        for (int[] bracket : brackets) {
            if (edge >= income) break;
            // Only the dollars between the previous edge and the income, capped at this bracket's upper edge.
            int taxed = Math.min(income, bracket[0]) - edge;
            tax += taxed * bracket[1] / 100.0;
            edge = bracket[0];
        }
        return tax;
    }
}
