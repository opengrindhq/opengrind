class Solution {
    public long[][] combineLikeTerms(long[] coefficients, int[] degrees) {
        List<long[]> combined = new ArrayList<>();
        for (int i = 0; i < coefficients.length; i++) {
            long coefficient = coefficients[i];
            int degree = degrees[i];
            int place = 0;
            while (place < combined.size() && combined.get(place)[1] != degree) place++;
            if (place == combined.size()) combined.add(new long[]{0, degree});
            combined.get(place)[0] += coefficient;
        }
        combined.sort((a, b) -> Long.compare(b[1], a[1]));
        List<long[]> result = new ArrayList<>();
        for (long[] entry : combined) {
            if (entry[0] != 0) result.add(entry);
        }
        return result.toArray(new long[0][]);
    }
}
