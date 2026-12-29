class Solution {
    public int minHealth(int[] damage, int armor) {
        long total = 0;
        int biggest = 0;
        for (int hit : damage) {
            total += hit;
            biggest = Math.max(biggest, hit);
        }
        int saved = Math.min(armor, biggest);
        return (int)(total - saved + 1);
    }
}
