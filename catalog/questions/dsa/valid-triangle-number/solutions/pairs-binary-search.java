class Solution {
    public int triangleNumber(int[] nums) {
        int[] sides = nums.clone();
        Arrays.sort(sides);
        int n = sides.length;
        int count = 0;
        for (int j = 0; j < n; j++) {
            for (int i = 0; i < j; i++) {
                int total = sides[i] + sides[j];
                int end = firstAtLeast(sides, total);
                int found = Math.max(0, end - (j + 1));
                count += found;
            }
        }
        return count;
    }

    // The first position whose length is target or more. It is the list's size when there is none.
    private int firstAtLeast(int[] sides, int target) {
        int low = 0, high = sides.length;
        while (low < high) {
            int middle = (low + high) / 2;
            if (sides[middle] < target) {
                low = middle + 1;
            } else {
                high = middle;
            }
        }
        return low;
    }
}
