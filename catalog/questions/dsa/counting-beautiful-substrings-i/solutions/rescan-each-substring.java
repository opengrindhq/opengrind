class Solution {
    public int beautifulSubstrings(String s, int k) {
        int n = s.length();
        int total = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                int vowels = 0, consonants = 0;
                for (int i = start; i <= end; i++) {
                    char letter = s.charAt(i);
                    if ("aeiou".indexOf(letter) >= 0) {
                        vowels++;
                    } else {
                        consonants++;
                    }
                }
                if (vowels == consonants) {
                    int product = vowels * consonants;
                    if (product % k == 0) {
                        total++;
                    }
                }
            }
        }
        return total;
    }
}
