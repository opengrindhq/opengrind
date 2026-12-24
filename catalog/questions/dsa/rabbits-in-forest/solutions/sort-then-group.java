class Solution {
    public int numRabbits(int[] answers) {
        int[] ordered = answers.clone();
        Arrays.sort(ordered);
        int total = 0;
        int i = 0;
        while (i < ordered.length) {
            int a = ordered[i];
            int j = i;
            while (j < ordered.length && ordered[j] == a) j++;
            int size = a + 1; // the rabbit itself and its a others
            int count = j - i;
            int groups = (count + size - 1) / size; // rounded up
            int rabbits = groups * size;
            total += rabbits;
            i = j;
        }
        return total;
    }
}
