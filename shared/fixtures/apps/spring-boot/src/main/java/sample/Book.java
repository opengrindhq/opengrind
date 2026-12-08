package sample;

import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;

@Entity
public class Book {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;
    private String title;
    private Integer published;

    protected Book() {}

    public Book(String title, Integer published) {
        this.title = title;
        this.published = published;
    }

    public Long getId() { return id; }
    public String getTitle() { return title; }
    public Integer getPublished() { return published; }
}
