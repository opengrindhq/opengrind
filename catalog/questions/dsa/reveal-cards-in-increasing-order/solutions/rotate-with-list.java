class Solution {
    public int[] deckRevealedIncreasing(int[] deck) {
        int n = deck.length;
        int[] sortedDeck = deck.clone();
        Arrays.sort(sortedDeck);
        List<Integer> positions = new ArrayList<>();
        for (int i = 0; i < n; i++) positions.add(i);
        int[] answer = new int[n];
        for (int value : sortedDeck) {
            // Taking the front of a list moves every later item one place forward.
            int position = positions.remove(0);
            answer[position] = value;
            if (!positions.isEmpty()) positions.add(positions.remove(0));
        }
        return answer;
    }
}
