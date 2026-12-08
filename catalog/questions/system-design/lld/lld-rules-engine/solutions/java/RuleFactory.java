import java.util.List;

/** Makes a rule from text parameters. */
interface RuleFactory {
    /** The rule, or null if the parameters do not fit. */
    Rule create(List<String> params);
}
