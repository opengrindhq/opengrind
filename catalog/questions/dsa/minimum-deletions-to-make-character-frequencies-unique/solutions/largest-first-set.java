class Solution {
    public int minDeletions(String s) {
        int[] freq = new int[26];
        for (char c : s.toCharArray()) {
            freq[c - 'a']++;
        }
        Arrays.sort(freq);
        Set<Integer> taken = new HashSet<>();
        int deletions = 0;
        for (int i = 25; i >= 0; i--) {
            int count = freq[i];
            while (count > 0 && taken.contains(count)) {
                count--;
                deletions++;
            }
            if (count > 0) {
                taken.add(count);
            }
        }
        return deletions;
    }
}
