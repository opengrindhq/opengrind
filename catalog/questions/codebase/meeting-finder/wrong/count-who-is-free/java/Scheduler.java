import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;

/** The scheduling service: everyone's calendar, and the questions people ask of them. */
public class Scheduler {
    private final Map<String, Person> people = new HashMap<>(); // names are compared exactly

    /** Sets when a person works each day, as "HH:MM" times. The default is 09:00 to 17:00. */
    public void setHours(String person, String start, String end) {
        person(person).setHours(start, end);
    }

    /** Marks a person busy from start up to end, as "YYYY-MM-DD HH:MM" times. */
    public void addBusy(String person, String start, String end) {
        person(person).addBusy(Clock.parseTime(start), Clock.parseTime(end));
    }

    /** Marks a person busy for every line of a calendar export, and returns how many busy times it read, counting any it ignores. */
    public int addCalendar(String person, String text) {
        List<int[]> times = Exports.readExport(text);
        Person target = person(person);
        for (int[] t : times) target.addBusy(t[0], t[1]);
        return times.size();
    }

    /** When the earliest meeting of this many minutes that everyone can make starts, or "" if none fits. */
    public String earliest(List<String> people, int minutes, String after, String before) {
        int lo = Clock.parseTime(after), hi = Clock.parseTime(before);
        if (minutes <= 0 || lo >= hi || people.isEmpty()) return "";
        Integer start = Finder.earliest(group(people), minutes, lo, hi);
        return start == null ? "" : Clock.formatTime(start);
    }

    /** When the earliest meeting of this many minutes that at least need of the people can make starts, or "". */
    public String earliestQuorum(List<String> people, int need, int minutes, String after, String before) {
        int lo = Clock.parseTime(after), hi = Clock.parseTime(before);
        if (minutes <= 0 || need <= 0 || lo >= hi) return "";
        Integer start = Finder.earliestQuorum(group(people), need, minutes, lo, hi);
        return start == null ? "" : Clock.formatTime(start);
    }

    /** Every stretch between after and before when everyone is working and not busy. */
    public List<String> freeSlots(List<String> people, String after, String before) {
        int lo = Clock.parseTime(after), hi = Clock.parseTime(before);
        List<String> out = new ArrayList<>();
        if (lo >= hi || people.isEmpty()) return out;
        for (int[] slot : Finder.groupFree(group(people), lo, hi)) out.add(Clock.formatSlot(slot[0], slot[1]));
        return out;
    }

    private Person person(String name) {
        return people.computeIfAbsent(name, Person::new);
    }

    /** The people named, each once. Someone never mentioned before works the default hours and is never busy. */
    private List<Person> group(List<String> names) {
        List<Person> group = new ArrayList<>();
        Set<String> seen = new HashSet<>();
        for (String name : names) {
            if (seen.add(name)) group.add(people.getOrDefault(name, new Person(name)));
        }
        return group;
    }
}
