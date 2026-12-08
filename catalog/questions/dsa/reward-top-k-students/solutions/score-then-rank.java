class Solution {
    public int[] topStudents(String[] positiveFeedback, String[] negativeFeedback, String[] report, int[] studentId, int k) {
        Set<String> good = new HashSet<>(Arrays.asList(positiveFeedback));
        Set<String> bad = new HashSet<>(Arrays.asList(negativeFeedback));
        Map<Integer, Integer> points = new HashMap<>();
        for (int i = 0; i < report.length; i++) {
            int score = 0;
            for (String word : report[i].split(" ")) {
                if (good.contains(word)) {
                    score += 3;
                } else if (bad.contains(word)) {
                    score -= 1;
                }
            }
            points.put(studentId[i], score);
        }
        Integer[] ranked = new Integer[studentId.length];
        for (int i = 0; i < ranked.length; i++) ranked[i] = studentId[i];
        Arrays.sort(ranked, (a, b) -> {
            int pa = points.get(a), pb = points.get(b);
            if (pa != pb) return Integer.compare(pb, pa);
            return Integer.compare(a, b);
        });
        int[] result = new int[k];
        for (int i = 0; i < k; i++) result[i] = ranked[i];
        return result;
    }
}
