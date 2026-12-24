class Solution {
    public int triangleNumber(int[] nums) {
        int[] sides = nums.clone();
        Arrays.sort(sides);
        int count = 0;
        for (int k = sides.length - 1; k >= 2; k--) {
            int longest = sides[k];
            int i = 0, j = k - 1;
            while (i < j) {
                int shortest = sides[i], mid = sides[j];
                int total = shortest + mid;
                if (total > longest) {
                    // Every position from i up to j - 1 also reaches past the longest side together with j.
                    int found = j - i;
                    count += found;
                    j--;
                } else {
                    i++;
                }
            }
        }
        return count;
    }
}
