class Solution {
    public int countPairs(int[] nums) {
        int n = nums.length;
        List<Set<Integer>> options = new ArrayList<>();
        for (int k = 0; k < n; k++) {
            char[] digits = Integer.toString(nums[k]).toCharArray();
            Set<Integer> reachable = new HashSet<>();
            reachable.add(nums[k]);
            for (int i = 0; i < digits.length; i++) {
                for (int j = i + 1; j < digits.length; j++) {
                    char[] swapped = digits.clone();
                    char tmp = swapped[i];
                    swapped[i] = swapped[j];
                    swapped[j] = tmp;
                    reachable.add(Integer.parseInt(new String(swapped)));
                }
            }
            options.add(reachable);
        }
        int count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                if (options.get(i).contains(nums[j]) || options.get(j).contains(nums[i])) {
                    count++;
                }
            }
        }
        return count;
    }
}
