// The inner checker throws, as a test library would; a thin outer class turns each thrown error into its message.
#include <stdexcept>
#include <string>
using namespace std;

class Checker {
    int val;

public:
    Checker(int val) : val(val) {}

    bool toBe(int other) {
        if (val != other) throw invalid_argument("Not Equal");
        return true;
    }

    bool notToBe(int other) {
        if (val == other) throw invalid_argument("Equal");
        return true;
    }
};

class Expect {
    Checker checker;

    string report(bool (Checker::*check)(int), int other) {
        try {
            return (checker.*check)(other) ? "true" : "false";
        } catch (const invalid_argument& e) {
            return e.what();
        }
    }

public:
    Expect(int val) : checker(val) {}

    string toBe(int other) {
        return report(&Checker::toBe, other);
    }

    string notToBe(int other) {
        return report(&Checker::notToBe, other);
    }
};
