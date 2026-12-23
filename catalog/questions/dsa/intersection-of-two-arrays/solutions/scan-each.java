class Solution {
    public int[] intersection(int[] nums1, int[] nums2) {
        List<Integer> result = new ArrayList<>();
        for (int x : nums1) {
            if (result.contains(x)) continue; // an earlier copy of x is already in the answer
            for (int y : nums2) {
                if (y == x) {
                    result.add(x);
                    break;
                }
            }
        }
        int[] answer = new int[result.size()];
        for (int i = 0; i < answer.length; i++) answer[i] = result.get(i);
        return answer;
    }
}
