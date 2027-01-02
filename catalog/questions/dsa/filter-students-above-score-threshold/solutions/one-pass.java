class Solution {
    public List<String> studentsAboveCutoff(String[] names, int[] scores) {
        List<String> kept = new ArrayList<>();
        for (int i = 0; i < names.length; i++) {
            String name = names[i];
            int score = scores[i];
            if (score > 80) kept.add(name);
        }
        return kept;
    }
}
