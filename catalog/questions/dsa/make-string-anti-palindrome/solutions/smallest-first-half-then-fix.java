class Solution {
    public String makeAntiPalindrome(String s) {
        int n = s.length(), m = n / 2;
        int[] count = new int[26];
        for (char ch : s.toCharArray()) count[ch - 'a']++;
        for (int c : count) if (c > m) return "-1";
        char[] letters = s.toCharArray();
        Arrays.sort(letters);
        String front = new String(letters, 0, m);
        int[] leftOver = count.clone();  // letters still to place in the back
        int[] facing = new int[26];      // open pairs with this letter in front
        for (char ch : front.toCharArray()) { leftOver[ch - 'a']--; facing[ch - 'a']++; }
        char[] back = new char[m];       // back[p] faces front[p], so the back reads from p = m - 1 down
        for (int p = m - 1; p >= 0; p--) {
            int mirror = front.charAt(p) - 'a';
            // After this pair, p pairs are open. A letter that needs more than p of them has to go here.
            List<Integer> mustGo = new ArrayList<>();
            for (int c = 0; c < 26; c++) if (leftOver[c] + facing[c] > p) mustGo.add(c);
            for (int letter = 0; letter < 26; letter++) {
                if (leftOver[letter] == 0 || letter == mirror) continue;
                boolean ok = true;
                for (int c : mustGo) if (c != letter && c != mirror) ok = false;
                if (ok) {
                    back[p] = (char) ('a' + letter);
                    leftOver[letter]--;
                    facing[mirror]--;
                    break;
                }
            }
        }
        return front + new StringBuilder(new String(back)).reverse();
    }
}
