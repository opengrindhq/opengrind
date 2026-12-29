class Solution {
    public int minRepairCost(String s, String t) {
        int[] sCount = new int[26];
        int[] tCount = new int[26];
        for (char letter : s.toCharArray()) sCount[letter - 'a']++;
        for (char letter : t.toCharArray()) tCount[letter - 'a']++;
        // A letter both strings have costs nothing, so pair those copies first.
        int[] sLeft = new int[26];
        int[] tLeft = new int[26];
        int left = 0;
        for (int i = 0; i < 26; i++) {
            int same = Math.min(sCount[i], tCount[i]);
            sLeft[i] = sCount[i] - same;
            tLeft[i] = tCount[i] - same;
            left += sLeft[i];
        }
        int sVowels = 0, tVowels = 0;
        for (char vowel : "aeiou".toCharArray()) {
            sVowels += sLeft[vowel - 'a'];
            tVowels += tLeft[vowel - 'a'];
        }
        int sConsonants = left - sVowels;
        int tConsonants = left - tVowels;
        // A vowel paired with a consonant costs 1, and it can go either way.
        int toConsonant = Math.min(sVowels, tConsonants);
        int toVowel = Math.min(sConsonants, tVowels);
        int crossing = toConsonant + toVowel;
        int allAtTwo = 2 * left;
        int total = allAtTwo - crossing;
        return total;
    }
}
