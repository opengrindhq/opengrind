class Solution {
    public int maxDifference(String s) {
        int[] counts = new int[26];
        for (char letter : s.toCharArray()) counts[letter - 'a']++;
        int mostOdd = 0;  // 0 means none kept yet
        int fewestEven = 0;
        for (int count : counts) {
            if (count == 0) continue;  // this letter isn't in s
            if (count % 2 == 1) {
                if (count > mostOdd) mostOdd = count;
            } else if (fewestEven == 0 || count < fewestEven) {
                fewestEven = count;
            }
        }
        return mostOdd - fewestEven;
    }
}
