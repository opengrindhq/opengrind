#include <vector>
using namespace std;

class OnceWrapper {
    bool ran = false;

public:
    OnceWrapper() {}

    vector<int> call(vector<int>& args) {
        if (ran) return {};
        ran = true;
        int total = 0;
        for (int x : args) total += x;
        return {total};
    }
};
