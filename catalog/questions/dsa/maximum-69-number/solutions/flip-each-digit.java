class Solution {
    public int maximum69Number(int num) {
        String s = Integer.toString(num);
        int best = num;
        for (int i = 0; i < s.length(); i++) {
            char flipped = s.charAt(i) == '9' ? '6' : '9';
            String candidate = s.substring(0, i) + flipped + s.substring(i + 1);
            best = Math.max(best, Integer.parseInt(candidate));
        }
        return best;
    }
}
