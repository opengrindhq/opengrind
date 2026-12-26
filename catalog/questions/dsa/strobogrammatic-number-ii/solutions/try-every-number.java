class Solution {
    public List<String> findStrobogrammatic(int n) {
        Map<Character, Character> turn = Map.of('0', '0', '1', '1', '6', '9', '8', '8', '9', '6');
        List<String> result = new ArrayList<>();
        long total = 1;
        for (int i = 0; i < n; i++) total *= 10;
        // Tries every number of up to n digits, then keeps the ones that read the same turned.
        for (long k = 0; k < total; k++) {
            String s = Long.toString(k);
            s = "0".repeat(n - s.length()) + s;
            boolean same = n == 1 || s.charAt(0) != '0';
            for (int i = 0; i < n && same; i++) {
                Character turned = turn.get(s.charAt(i));
                same = turned != null && turned == s.charAt(n - 1 - i);
            }
            if (same) result.add(s);
        }
        return result;
    }
}
