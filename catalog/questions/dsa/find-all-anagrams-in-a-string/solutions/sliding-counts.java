class Solution {
    public int[] findAnagrams(String s, String p) {
        int size = p.length(), n = s.length();
        if (size > n) return new int[0];
        int[] need = new int[26]; // how many of each letter p has
        int[] have = new int[26]; // how many of each letter the stretch has
        for (int i = 0; i < size; i++) need[p.charAt(i) - 'a']++;
        List<Integer> result = new ArrayList<>();
        for (int end = 0; end < n; end++) {
            int start = Math.max(0, end - size + 1);
            int length = end - start + 1; // shorter than size until the first stretch is full
            int entering = s.charAt(end) - 'a';
            have[entering]++;
            if (end >= size) {
                int leaving = s.charAt(end - size) - 'a';
                have[leaving]--;
            }
            if (length == size && Arrays.equals(have, need)) result.add(start);
        }
        return result.stream().mapToInt(Integer::intValue).toArray();
    }
}
