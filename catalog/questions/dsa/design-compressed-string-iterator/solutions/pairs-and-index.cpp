#include <cctype>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class StringIterator {
    // Each run: its letter and how many copies are left.
    vector<pair<char, long long>> runs;
    size_t index = 0;  // the current run

    void passUsedUp() {
        while (index < runs.size() && runs[index].second == 0) index++;
    }

public:
    StringIterator(string compressedString) {
        size_t i = 0, n = compressedString.size();
        while (i < n) {
            char letter = compressedString[i++];
            long long count = 0;
            while (i < n && isdigit((unsigned char)compressedString[i])) {
                count = count * 10 + (compressedString[i++] - '0');
            }
            runs.push_back({letter, count});
        }
    }

    char next() {
        passUsedUp();
        if (index == runs.size()) return ' ';
        auto& run = runs[index];
        run.second--;
        return run.first;
    }

    bool hasNext() {
        passUsedUp();
        return index < runs.size();
    }
};
