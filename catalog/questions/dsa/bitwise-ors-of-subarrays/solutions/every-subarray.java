class Solution {
    public int subarrayBitwiseOrs(int[] arr) {
        Set<Integer> everything = new HashSet<>();
        for (int start = 0; start < arr.length; start++) {
            int acc = 0;
            for (int end = start; end < arr.length; end++) {
                acc |= arr[end];  // the OR of the run from start to end
                everything.add(acc);
            }
        }
        return everything.size();
    }
}
