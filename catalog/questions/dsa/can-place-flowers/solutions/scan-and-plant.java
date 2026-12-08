class Solution {
    public boolean canPlaceFlowers(int[] flowerbed, int n) {
        int planted = 0;
        boolean prevTaken = false;
        for (int i = 0; i < flowerbed.length; i++) {
            boolean nextTaken = i + 1 < flowerbed.length && flowerbed[i + 1] == 1;
            if (flowerbed[i] == 0 && !prevTaken && !nextTaken) {
                planted++;
                prevTaken = true;
            } else {
                prevTaken = flowerbed[i] == 1;
            }
        }
        return planted >= n;
    }
}
