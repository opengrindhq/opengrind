class Solution {
    private int n;

    public int countVowelStrings(int n) {
        this.n = n;
        int total = 0;
        for (int first = 0; first < 5; first++) {
            int found = extend(1, first);
            total += found;
        }
        return total;
    }

    // How many ways `length` letters that end in vowel `last` can grow to n letters.
    private int extend(int length, int last) {
        if (length == n) return 1;
        int count = 0;
        for (int v = last; v < 5; v++) {  // never back to an earlier vowel
            count += extend(length + 1, v);
        }
        return count;
    }
}
