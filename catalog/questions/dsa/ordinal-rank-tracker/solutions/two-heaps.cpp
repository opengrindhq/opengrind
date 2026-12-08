#include <queue>
#include <string>
#include <vector>
using namespace std;

struct Place {
    string name;
    int score;
};

// True when a ranks above b.
struct Better {
    bool operator()(const Place& a, const Place& b) const {
        if (a.score != b.score) return a.score > b.score;
        return a.name < b.name;
    }
};

// True when a ranks below b.
struct Worse {
    bool operator()(const Place& a, const Place& b) const {
        return Better()(b, a);
    }
};

class SORTracker {
    // top holds the best places returned so far, with the worst of them on top.
    priority_queue<Place, vector<Place>, Better> top;
    // rest holds every other place, with the best of them on top.
    priority_queue<Place, vector<Place>, Worse> rest;

public:
    SORTracker() {}

    void add(string name, int score) {
        top.push({name, score});
        rest.push(top.top());
        top.pop();
    }

    string get() {
        Place best = rest.top();
        rest.pop();
        top.push(best);
        return top.top().name;
    }
};
