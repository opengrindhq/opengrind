class Solution {
    public int countPairs(int[] nums) {
        int count = 0;
        for (int i = 0; i < nums.length - 1; i++) {
            for (int j = i + 1; j < nums.length; j++) {
                int x = nums[i];
                int y = nums[j];
                List<Integer> fromX = oneSwap(x);
                List<Integer> fromY = oneSwap(y);
                // One swap on either side is enough; a swap on both sides is not allowed.
                if (x == y || fromX.contains(y) || fromY.contains(x)) {
                    count++;
                }
            }
        }
        return count;
    }

    // Every value one swap of two digits can make from x.
    private List<Integer> oneSwap(int x) {
        char[] digits = Integer.toString(x).toCharArray();
        List<Integer> made = new ArrayList<>();
        for (int a = 0; a < digits.length - 1; a++) {
            for (int b = a + 1; b < digits.length; b++) {
                char[] swapped = digits.clone();
                swapped[a] = digits[b];
                swapped[b] = digits[a];
                made.add(Integer.parseInt(new String(swapped)));
            }
        }
        return made;
    }
}
