import java.util.Arrays;

class Solution {
    private static class Finish {
        final long cost;
        final String text;

        Finish(long cost, String text) {
            this.cost = cost;
            this.text = text;
        }
    }

    // The cheapest good text for rest, with its cost. The first in dictionary order wins a tie.
    private Finish finish(String rest) {
        if (rest.isEmpty()) return new Finish(0, "");
        long best = Long.MAX_VALUE;
        String bestText = "";
        for (int size = 3; size <= rest.length(); size++) {
            int left = rest.length() - size;
            if (left == 1 || left == 2) continue; // too few letters left to make a run
            char[] ordered = rest.substring(0, size).toCharArray();
            Arrays.sort(ordered);
            char letter = ordered[(size - 1) / 2]; // the middle letter is the cheapest to match
            long price = 0;
            for (int j = 0; j < size; j++) price += Math.abs(rest.charAt(j) - letter);
            String block = String.valueOf(letter).repeat(size);
            Finish after = finish(rest.substring(size));
            long total = price + after.cost;
            String text = block + after.text;
            if (total < best || (total == best && text.compareTo(bestText) < 0)) {
                best = total;
                bestText = text;
            }
        }
        return new Finish(best, bestText);
    }

    public String minCostGoodCaption(String caption) {
        return finish(caption).text;
    }
}
