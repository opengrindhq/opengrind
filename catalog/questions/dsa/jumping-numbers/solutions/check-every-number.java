class Solution {
    public int[] jumpingNumbers(int n) {
        List<Integer> result = new ArrayList<>();
        for (int x = 0; x <= n; x++) {
            String s = Integer.toString(x);
            boolean jumping = true;
            for (int i = 0; i + 1 < s.length(); i++) {
                if (Math.abs(s.charAt(i) - s.charAt(i + 1)) != 1) {
                    jumping = false;
                    break;
                }
            }
            if (jumping) result.add(x);
        }
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
