class Solution {
    public int minTowers(int[] arr) {
        // tops[i] is the top cube of tower i. The tops never go down from left to right.
        int[] tops = new int[arr.length];
        int size = 0;
        for (int cube : arr) {
            // Binary search for the first top that is larger than the cube.
            int lo = 0, hi = size;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (tops[mid] <= cube) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            tops[lo] = cube;
            if (lo == size) size++;
        }
        return size;
    }
}
