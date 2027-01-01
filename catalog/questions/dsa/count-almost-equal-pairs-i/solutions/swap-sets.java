class Solution {
    public int countPairs(int[] nums) {
        int n = nums.length;
        // options.get(k) is the number itself (no swap) plus every value one digit swap can make.
        List<Set<Integer>> options = new ArrayList<>();
        for (int x : nums) {
            options.add(new HashSet<>(List.of(x)));
        }
        for (int k = 0; k < n; k++) {
            char[] digits = Integer.toString(nums[k]).toCharArray();
            for (int a = 0; a < digits.length - 1; a++) {
                for (int b = a + 1; b < digits.length; b++) {
                    char[] swapped = digits.clone();
                    swapped[a] = digits[b];
                    swapped[b] = digits[a];
                    int value = Integer.parseInt(new String(swapped));
                    options.get(k).add(value);
                }
            }
        }

        int count = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int x = nums[i];
                int y = nums[j];
                Set<Integer> fromX = options.get(i);
                Set<Integer> fromY = options.get(j);
                // One swap on either side is enough; a swap on both sides is not allowed.
                if (fromX.contains(y) || fromY.contains(x)) {
                    count++;
                }
            }
        }
        return count;
    }
}
