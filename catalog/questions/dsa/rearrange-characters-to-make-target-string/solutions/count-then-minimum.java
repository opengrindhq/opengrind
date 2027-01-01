class Solution {
    public int rearrangeCharacters(String s, String target) {
        int[] supply = new int[26]; // how many of each letter s has
        for (int i = 0; i < s.length(); i++) supply[s.charAt(i) - 'a']++;
        int[] need = new int[26]; // how many of each letter one copy uses
        for (int i = 0; i < target.length(); i++) need[target.charAt(i) - 'a']++;

        int best = s.length(); // never too low: each letter below can only lower it
        for (int wanted = 0; wanted < 26; wanted++) {
            if (need[wanted] == 0) continue; // the target doesn't use this letter
            int have = supply[wanted];
            int limit = have / need[wanted]; // the copies this one letter is enough for
            best = Math.min(best, limit);
        }
        return best;
    }
}
