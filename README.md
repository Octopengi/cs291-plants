# Nu-Genes

![usu](https://github.com/Octopengi/cs291-plants/blob/main/logos/Nu-Genes_Logo.png?raw=true)

## Problem Statement
Very often, when students are studying genetics, it can be difficult to understand the full extent as to how genes behave and blend when parents produce offspring. Despite early on being taught about dominant and nondominant genes, it is still commonly misunderstood that many kinds of genes are a fifty-fifty split in offspring.

## Solution
Nu-User is developing an educational piece of software that simulates the crossbreeding of different species of flowers, permitting users to freely crossbreed different flowers and witness the outcomes. Everytime a crossbreed is produced, the program will walk the user through how each gene participated in creating the offspring, as well as pointing out any discrepancies the user may find.

The goal isn't to create a 100% accurate to real life simulation, where hundreds of real flower breeds can be studied, produced, and experimented with. Rather, the goal is to provide a generalized, hands-on environment where students can observe how genes generally interact with each other, and where students can visually build there understanding and expectations of gene behaviors.

## Target Market
This product is intended not just for students, but for any individual who is curious about studying how genes truly play a part in the production of offspring. This product will provide a visual entry into observing how genes behave, through the visually simple subject of flowers.

## Why is this valuable?
This application provides a virtual, hands-on environment in which students or independent learners are able to experiment with crossbreeding flowers, so that they may develop a stronger understanding of genes through real time examples. On top of that, users will be able to test themselves on their knowledge through practice quizes with questions such as:
- "Given the genes of Plant A and Plant B, would they be able to produce Plant C as an offspring?"
- "Given the genes of Plant A and Plant B, what is the probability of offspring Plant C developing trait X?"
- "Given the genes of Plants 1-4, pick two plants A and B that could produce Plant C as an offspring."
Not only will learners be able to witness the results of crossbreeding flowers, they will also be able to prove their understanding of genetic patterns.

To provide a widely accessible, platform-independent product, this program will be available on a free to access webpage.

## How will we make money?
Donations page

## MVP Features (Minimum Viable Product)
- One and two trait crosses (Determines how many letters are used to represent a trait | two-trait crosses represent allelic pairs of traits)
- Simulate offspring

## Timeline + Division of Work

### Week 1: Research necessary genes and how they interact / Pick a sample set of genes to simulate
- Prachi: Research different types of genes | Pick a sample set of genes | Pick a sample flower species to be simulated in the project [In conjunction with Dennis]
- Dennis: Look into probabilities and statistics with gene crossing [In conjunction with Prachi]
- Angel: Determine the best way to host a web page for the final product | Look into how to integrate a unity web build onto a web page
- Keegan: Craft project name ideas | Draft a logo

### Week 2: Draft and develop the framework and data structures to be used for the simulation
- Prachi: Organize research findings to be put into a codified structure [In conjunction with Dennis]
- Dennis: Organize research findings to be put into a codified structure [In conjunction with Prachi] | Present algorithms / equations to be used in genetically simulating crossbreeding [In conjunction with Keegan]
- Angel: Work on hosing a web page for a unity project
- Keegan: Creating data structures to be used in a crossbreeding simulation | Implementing crossbreeding functions [In conjunction with Dennis] | Determine the best way to graphically represent modularly generated flowers in a Unity environment

### Week 3: Implementing the framework and web page of the final product
- Prachi: Fill in the Sources and References section with verified sources on genetics. Write test cases of known crosses with correct results, to validate the simulation in Week 4
- Dennis: Developing probability based quiz questions and answers to be implemented in the self-quiz portion of the project [In conjunction with Keegan]
- Angel: Prove the ability to run a web build of a Unity project on a web page [In conjunction with Keegan] | Make any necessary display adjustments
- Keegan: Provide a demo web build of a Unity project to display on a web page, and make appropriate UI adjustments [In conjunction with Angel] | Develop code and UI for the self-quiz portion of the program [In conjunction with Dennis]

### Week 4: Demoing programs and validating outputs
- Prachi: 
- Dennis: Reaching out to local biology professors for program demoing
- Angel: 
- Keegan: 

### Week 5: 
- Prachi: 
- Dennis: 
- Angel: 
- Keegan: 

## Team Roles + Responsibilities

Keegan Wills: Main Unity Developer

Dennis Shvabskiy: Mathematical and Data Structures Architect

Prachi Patel: Genetics Researcher and Tester

Angel Bahamon: Main Web Developer

## Viability: Proving This Works
Testing with biology professors

## Scalability
- Chi square checks (Determining if two variables have influence over each other)
- - This is a feature that we would like to implement into this project later in the future

## Sources and References
- OpenStax.org | Textbook Resources on Gene Inheritance
- - https://openstax.org/books/concepts-biology/pages/8-2-laws-of-inheritance
- - https://openstax.org/books/concepts-biology/pages/8-3-extensions-of-the-laws-of-inheritance
- National Institute of Health
- - https://pmc.ncbi.nlm.nih.gov/articles/PMC3189816/
- LibreTexts | Punnett Squares, and Chi-Squares
- - https://bio.libretexts.org/Bookshelves/Biotechnology/Bio-OER_(CUNY)/09%3A_Genetics/9.04%3A_Probability_and_Chi-Square_Analysis