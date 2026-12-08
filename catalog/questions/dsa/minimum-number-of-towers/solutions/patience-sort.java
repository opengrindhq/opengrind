class Solution {
    public int minTowers(int[] arr) {
        int[] tops = new int[arr.length];
        int size = 0;
        for (int cube : arr) {
            int lo = 0, hi = size;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (tops[mid] <= cube) lo = mid + 1;
                else hi = mid;
            }
            tops[lo] = cube;
            if (lo == size) size++;
        }
        return size;
    }
}
