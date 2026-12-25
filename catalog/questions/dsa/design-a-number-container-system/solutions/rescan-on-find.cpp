#include <unordered_map>
using namespace std;

class NumberContainers {
public:
    NumberContainers() {}

    void change(int index, int number) {
        numberAt[index] = number;
    }

    int find(int number) {
        int best = -1;
        for (const auto& [index, held] : numberAt) {
            if (held == number && (best == -1 || index < best)) best = index;
        }
        return best;
    }

private:
    unordered_map<int, int> numberAt;  // index -> the number it holds now
};
