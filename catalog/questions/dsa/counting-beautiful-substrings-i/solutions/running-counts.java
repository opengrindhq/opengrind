class Solution {
    public int beautifulSubstrings(String s, int k) {
        int n = s.length();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int vowels = 0, consonants = 0;
            for (int end = start; end < n; end++) {
                if ("aeiou".indexOf(s.charAt(end)) >= 0) {
                    vowels++;
                } else {
                    consonants++;
                }
                if (vowels == consonants && vowels * consonants % k == 0) {
                    total++;
                }
            }
        }
        return total;
    }
}
