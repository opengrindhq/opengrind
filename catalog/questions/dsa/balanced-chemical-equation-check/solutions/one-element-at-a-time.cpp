#include <cctype>
#include <string>
#include <unordered_set>
#include <utility>
#include <vector>
using namespace std;

static vector<string> splitMolecules(const string& side) {
    vector<string> molecules(1);
    for (char c : side) {
        if (c == '+') molecules.push_back("");
        else molecules.back() += c;
    }
    return molecules;
}

// Adds an entry to entries for every element name on one side, with its atoms.
static void readSide(const vector<string>& molecules, vector<pair<string, long long>>& entries) {
    for (const string& molecule : molecules) {
        size_t i = 0;
        long long coefficient = 0;
        while (i < molecule.size() && isdigit((unsigned char)molecule[i])) {
            coefficient = coefficient * 10 + (molecule[i] - '0');
            i++;
        }
        if (coefficient == 0) coefficient = 1;  // no number in front means one molecule
        while (i < molecule.size()) {
            size_t start = i;
            i++;
            while (i < molecule.size() && islower((unsigned char)molecule[i])) i++;
            string element = molecule.substr(start, i - start);
            long long count = 0;
            while (i < molecule.size() && isdigit((unsigned char)molecule[i])) {
                count = count * 10 + (molecule[i] - '0');
                i++;
            }
            if (count == 0) count = 1;  // no number after the name means one atom
            long long atoms = coefficient * count;
            entries.push_back({element, atoms});
        }
    }
}

static long long totalOf(const string& element, const vector<pair<string, long long>>& entries) {
    long long total = 0;
    for (const auto& [name, atoms] : entries) {
        if (name == element) total += atoms;
    }
    return total;
}

class Solution {
public:
    bool isBalanced(string equation) {
        string compact;
        for (char c : equation) if (c != ' ') compact += c;
        size_t eq = compact.find('=');
        vector<string> leftMolecules = splitMolecules(compact.substr(0, eq));
        vector<string> rightMolecules = splitMolecules(compact.substr(eq + 1));
        vector<pair<string, long long>> leftEntries, rightEntries;
        readSide(leftMolecules, leftEntries);
        readSide(rightMolecules, rightEntries);
        vector<string> elements;  // each name once
        unordered_set<string> seen;
        for (const auto* entries : {&leftEntries, &rightEntries}) {
            for (const auto& entry : *entries) {
                if (seen.insert(entry.first).second) elements.push_back(entry.first);
            }
        }
        for (const string& element : elements) {
            long long leftTotal = totalOf(element, leftEntries);
            long long rightTotal = totalOf(element, rightEntries);
            if (leftTotal != rightTotal) return false;
        }
        return true;
    }
};
