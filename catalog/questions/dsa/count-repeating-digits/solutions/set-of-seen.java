class Solution {
    public int countRepeatingDigits(int n) {
        Set<Character> seen = new HashSet<>();
        int repeats = 0;
        for (char d : String.valueOf(n).toCharArray()) {
            if (seen.contains(d)) repeats++;
            else seen.add(d);
        }
        return repeats;
    }
}
