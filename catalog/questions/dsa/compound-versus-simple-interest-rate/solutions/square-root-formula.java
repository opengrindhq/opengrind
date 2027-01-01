class Solution {
    public int findRate(int principal, int difference) {
        // Cut the principal into 10,000 equal parts. The difference is rate * rate of them.
        double parts = (double) difference * 10000 / principal;
        return (int) Math.round(Math.sqrt(parts));
    }
}
