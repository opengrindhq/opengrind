import java.util.ArrayList;
import java.util.List;

class Solution {
    public String reverseSquareEvenDigits(int n) {
        String text = Integer.toString(n);
        String flipped = new StringBuilder(text).reverse().toString();
        long back = Long.parseLong(flipped); // a number has no leading zeros, so they drop away here
        String square = Long.toString(back * back);
        List<String> kept = new ArrayList<>();
        for (char digit : square.toCharArray()) {
            if ("02468".indexOf(digit) >= 0) kept.add(String.valueOf(digit));
        }
        return String.join(" ", kept);
    }
}
