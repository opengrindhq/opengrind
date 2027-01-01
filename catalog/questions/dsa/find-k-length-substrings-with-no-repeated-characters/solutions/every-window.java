class Solution {
    public int countDistinctKSubstrings(String s, int k) {
        int total = 0;
        for (int start = 0; start + k <= s.length(); start++) {
            String window = s.substring(start, start + k);
            Set<Character> letters = new HashSet<>();
            for (char ch : window.toCharArray()) letters.add(ch);
            if (letters.size() == k) total++;
        }
        return total;
    }
}
