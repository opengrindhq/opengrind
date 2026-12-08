import java.util.Arrays;
import java.util.StringJoiner;

/** A version such as 1.4.2. Versions order by their numbers, the first number first. */
final class Version implements Comparable<Version> {
    final int[] numbers;

    Version(int[] numbers) {
        this.numbers = numbers.clone();
    }

    int major() {
        return numbers[0];
    }

    /** The Version that text such as "1.4.2" or "2.0" stands for. Throws BadVersion for anything else. */
    static Version parse(String text) {
        String[] parts = text.strip().split("\\.", -1);
        if (parts.length < 1 || parts.length > 3) throw new BadVersion(text);
        int[] numbers = new int[parts.length];
        for (int i = 0; i < parts.length; i++) {
            String part = parts[i];
            if (part.isEmpty() || !part.chars().allMatch(Character::isDigit) || (part.length() > 1 && part.charAt(0) == '0')) {
                throw new BadVersion(text);
            }
            numbers[i] = Integer.parseInt(part);
        }
        return new Version(numbers);
    }

    /** Whether the text reads as a version. */
    static boolean isVersion(String text) {
        try {
            parse(text);
            return true;
        } catch (BadVersion e) {
            return false;
        }
    }

    @Override
    public int compareTo(Version other) {
        return Arrays.compare(numbers, other.numbers);
    }

    @Override
    public boolean equals(Object other) {
        return other instanceof Version v && Arrays.equals(numbers, v.numbers);
    }

    @Override
    public int hashCode() {
        return Arrays.hashCode(numbers);
    }

    @Override
    public String toString() {
        StringJoiner text = new StringJoiner(".");
        for (int number : numbers) text.add(Integer.toString(number));
        return text.toString();
    }
}

/** Text that isn't a version. */
class BadVersion extends IllegalArgumentException {
    BadVersion(String text) {
        super("not a version: '" + text + "'");
    }
}
