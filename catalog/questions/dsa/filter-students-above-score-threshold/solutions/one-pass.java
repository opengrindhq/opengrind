class Solution {
    public List<String> studentsAboveCutoff(String[] names, int[] scores) {
        List<String> out = new ArrayList<>();
        for (int i = 0; i < names.length; i++) {
            if (scores[i] > 80) out.add(names[i]);
        }
        return out;
    }
}
