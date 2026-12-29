import java.util.ArrayList;
import java.util.List;

class Solution {
    public String nthNumber(int n) {
        // ways[k][s]: strings of k digits (leading zeros allowed) whose digits add up to s
        List<long[]> ways = new ArrayList<>();
        ways.add(new long[11]);
        ways.get(0)[0] = 1;
        long place = n; // where the answer stands among the numbers not skipped yet
        int length = 1;
        while (true) {
            // The first digit d is 1 to 9; the other length - 1 digits add up to 10 - d.
            long count = 0;
            for (int d = 1; d <= 9; d++) count += ways.get(length - 1)[10 - d];
            if (place <= count) break;
            place -= count;
            // The next row: put a digit d in front of a string that is one digit shorter.
            long[] row = new long[11];
            for (int s = 0; s <= 10; s++)
                for (int d = 0; d <= 9 && d <= s; d++)
                    row[s] += ways.get(length - 1)[s - d];
            ways.add(row);
            length++;
        }
        StringBuilder digits = new StringBuilder();
        int rem = 10;
        for (int pos = 0; pos < length; pos++) {
            int left = length - pos - 1;
            int start = pos == 0 ? 1 : 0;
            for (int d = start; d <= 9 && d <= rem; d++) {
                int rest = rem - d; // what the digits after this one must add up to
                long block = ways.get(left)[rest];
                if (place <= block) {
                    digits.append((char) ('0' + d));
                    rem = rest;
                    break;
                }
                place -= block;
            }
        }
        return digits.toString();
    }
}
