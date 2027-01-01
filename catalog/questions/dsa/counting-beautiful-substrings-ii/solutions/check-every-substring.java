class Solution {
    public long beautifulSubstrings(String s, int k) {
        long count = 0;
        for (int start = 0; start < s.length(); start++) {
            long vowels = 0, consonants = 0;
            for (int end = start; end < s.length(); end++) {
                if ("aeiou".indexOf(s.charAt(end)) >= 0) {
                    vowels++;
                } else {
                    consonants++;
                }
                long product = vowels * consonants;
                if (vowels == consonants && product % k == 0) count++;
            }
        }
        return count;
    }
}
