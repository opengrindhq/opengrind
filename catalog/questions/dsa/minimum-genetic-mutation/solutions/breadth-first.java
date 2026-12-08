class Solution {
    public int minMutation(String startGene, String endGene, String[] bank) {
        if (startGene.equals(endGene)) return 0;
        Set<String> genes = new HashSet<>(Arrays.asList(bank));
        Set<String> seen = new HashSet<>();
        seen.add(startGene);
        Deque<String> genesQueue = new ArrayDeque<>();
        Deque<Integer> stepsQueue = new ArrayDeque<>();
        genesQueue.add(startGene);
        stepsQueue.add(0);
        char[] letters = {'A', 'C', 'G', 'T'};
        while (!genesQueue.isEmpty()) {
            String gene = genesQueue.poll();
            int steps = stepsQueue.poll();
            for (int i = 0; i < gene.length(); i++) {
                for (char letter : letters) {
                    if (letter == gene.charAt(i)) continue;
                    String next = gene.substring(0, i) + letter + gene.substring(i + 1);
                    if (!genes.contains(next) || seen.contains(next)) continue;
                    if (next.equals(endGene)) return steps + 1;
                    seen.add(next);
                    genesQueue.add(next);
                    stepsQueue.add(steps + 1);
                }
            }
        }
        return -1;
    }
}
