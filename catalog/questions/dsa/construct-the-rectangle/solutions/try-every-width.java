class Solution {
    public int[] constructRectangle(int area) {
        int[] best = {area, 1};
        for (int width = 1; width <= area; width++) {
            int remainder = area % width;
            if (remainder == 0) {
                int length = area / width;
                if (width <= length) best = new int[] {length, width};
            }
        }
        return best;
    }
}
