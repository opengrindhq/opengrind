class Solution {
    public int[] stringIndices(String[] wordsContainer, String[] wordsQuery) {
        int[] answers = new int[wordsQuery.length];
        for (int q = 0; q < wordsQuery.length; q++) {
            String query = wordsQuery[q];
            int bestIndex = -1, bestShared = -1, bestLength = 0;
            for (int index = 0; index < wordsContainer.length; index++) {
                String word = wordsContainer[index];
                int length = word.length(), shared = 0;
                while (shared < length && shared < query.length()
                        && word.charAt(length - 1 - shared) == query.charAt(query.length() - 1 - shared)) {
                    shared++;
                }
                if (shared > bestShared || (shared == bestShared && length < bestLength)) {
                    bestIndex = index;
                    bestShared = shared;
                    bestLength = length;
                }
            }
            answers[q] = bestIndex;
        }
        return answers;
    }
}
