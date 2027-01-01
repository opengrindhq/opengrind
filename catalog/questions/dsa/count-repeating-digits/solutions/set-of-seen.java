class Solution {
    public int countRepeatingDigits(int n) {
        Set<Character> seen = new HashSet<>();
        int repeats = 0;
        for (char digit : String.valueOf(n).toCharArray()) {
            if (seen.contains(digit)) repeats++;
            else seen.add(digit);
        }
        return repeats;
    }
}
