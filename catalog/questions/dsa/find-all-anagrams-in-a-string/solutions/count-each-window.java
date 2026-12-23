class Solution {
    public int[] findAnagrams(String s, String p) {
        int size = p.length(), n = s.length();
        int[] need = new int[26]; // how many of each letter p has
        for (int i = 0; i < size; i++) need[p.charAt(i) - 'a']++;
        List<Integer> result = new ArrayList<>();
        for (int start = 0; start <= n - size; start++) {
            int[] have = new int[26]; // how many of each letter the stretch has
            for (int place = start; place < start + size; place++) have[s.charAt(place) - 'a']++;
            if (Arrays.equals(have, need)) result.add(start);
        }
        return result.stream().mapToInt(Integer::intValue).toArray();
    }
}
