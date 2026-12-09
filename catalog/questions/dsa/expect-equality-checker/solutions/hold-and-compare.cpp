#include <string>
using namespace std;

class Expect {
    int val;

public:
    Expect(int val) : val(val) {}

    string toBe(int other) {
        return val == other ? "true" : "Not Equal";
    }

    string notToBe(int other) {
        return val != other ? "true" : "Equal";
    }
};
