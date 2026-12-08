class Solution {
    public int findRate(int principal, int difference) {
        return (int) Math.round(Math.sqrt((double) difference * 10000 / principal));
    }
}
