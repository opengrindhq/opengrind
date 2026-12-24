class Solution {
    public int minDeletions(String s) {
        int[] counts = new int[26];
        for (int i = 0; i < s.length(); i++) {
            counts[s.charAt(i) - 'a']++;
        }
        Arrays.sort(counts);
        Set<Integer> taken = new HashSet<>();
        int deletions = 0;
        for (int i = 25; i >= 0; i--) {
            int before = counts[i];
            int count = before;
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
