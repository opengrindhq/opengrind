class Solution {
    public int[] separateDigits(int[] nums) {
        List<Integer> answer = new ArrayList<>();
        for (int x : nums) {
            String text = String.valueOf(x);
            for (char c : text.toCharArray()) {
                answer.add(c - '0');
            }
        }
        int[] out = new int[answer.size()];
        for (int i = 0; i < out.length; i++) out[i] = answer.get(i);
        return out;
    }
}
