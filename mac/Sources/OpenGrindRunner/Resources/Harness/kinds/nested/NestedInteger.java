import java.util.ArrayList;
import java.util.List;

/** An integer, or a list of nested integers. */
class NestedInteger {
    private Integer value;
    private List<NestedInteger> list = new ArrayList<>();

    /** An empty list. */
    public NestedInteger() {}

    public NestedInteger(int value) { this.value = value; }

    public boolean isInteger() { return value != null; }

    /** 0 for a list. */
    public Integer getInteger() { return value == null ? 0 : value; }

    public void setInteger(int value) {
        this.value = value;
        list = new ArrayList<>();
    }

    public void add(NestedInteger ni) { list.add(ni); }

    /** Empty for an integer. */
    public List<NestedInteger> getList() { return value == null ? list : new ArrayList<>(); }
}
